/*
 * Done by: Cheng Zhi Wen
 */
package data_visualisation;

import java.io.IOException;
import java.net.URI;
import java.util.Date;

import org.apache.hadoop.conf.Configuration;
import org.apache.hadoop.fs.Path;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.LongWritable;
import org.apache.hadoop.io.Text;

import org.apache.hadoop.mapreduce.Job;
import org.apache.hadoop.mapreduce.lib.chain.ChainMapper;
import org.apache.hadoop.mapreduce.lib.input.FileInputFormat;
import org.apache.hadoop.mapreduce.lib.output.FileOutputFormat;


public class Group5 {	
	public static void main(String[] args) throws Exception {
        // TODO Auto-generated method stub
        Configuration vacConf = new Configuration();
        Job vacJob = Job.getInstance(vacConf, "Vaccination");

        vacJob.setJarByClass(Driver_average_vaccination_ratio_new_cases.class);

        vacJob.setMapperClass(average_vaccination_ratio_new_cases_Mapper.class);
        vacJob.setCombinerClass(average_vaccination_ratio_new_cases_Reducer.class);
        vacJob.setReducerClass(average_vaccination_ratio_new_cases_Reducer.class);

        vacJob.setOutputKeyClass(Text.class);
        vacJob.setOutputValueClass(Text.class);

        Path inputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path outputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/average_vaccination_ratio_new_cases/" + new Date().getTime()); //use run-timeas output folder

        FileInputFormat.addInputPath(vacJob, inputPath);
        FileOutputFormat.setOutputPath(vacJob, outputPath);

        
        
        
        Configuration DensityConf = new Configuration();
        Job densityJob = Job.getInstance(DensityConf, "Density");

        densityJob.setJarByClass(Driver_TotalCase_popDensity_ratio.class);

        densityJob.setMapperClass(TotalCase_popDensity_ratio_Mapper.class);
        densityJob.setCombinerClass(TotalCase_popDensity_ratio_Reducer.class);
        densityJob.setReducerClass(TotalCase_popDensity_ratio_Reducer.class);

        densityJob.setOutputKeyClass(Text.class);
        densityJob.setOutputValueClass(Text.class);

        Path densityInputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path densityOutputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/totalCase_populationDensity_ratio/" + new Date().getTime()); //use run-timeas output folder

        FileInputFormat.addInputPath(densityJob, densityInputPath);
        FileOutputFormat.setOutputPath(densityJob, densityOutputPath);
        
        
        Configuration deathConf = new Configuration();
        Job deathJob = Job.getInstance(deathConf, "Death");

        deathJob.setJarByClass(Driver_TotalDeath_HealthRanking.class);

        deathJob.setMapperClass(TotalDeath_HealthRanking_Mapper.class);
        deathJob.setCombinerClass(TotalDeath_HealthRanking_Reducer.class);
        deathJob.setReducerClass(TotalDeath_HealthRanking_Reducer.class);

        deathJob.setOutputKeyClass(Text.class);
        deathJob.setOutputValueClass(Text.class);

        Path deathInputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path deathOutputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/totaldeath_healthrate/" + new Date().getTime()); //use run-timeas output folder

        FileInputFormat.addInputPath(deathJob, deathInputPath);
        FileOutputFormat.setOutputPath(deathJob, deathOutputPath);
        
        
        Configuration testConf = new Configuration();
        Job testJob = Job.getInstance(testConf, "TestCase");
        testJob.setJarByClass(DriverCase.class);
        Path inPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/country.csv");
        Path outPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/output/" + new Date().getTime());
        outPath.getFileSystem(testConf).delete(outPath, true);

        //Put this file to distributed cache so we can use it to join
        testJob.addCacheFile(new URI("hdfs://localhost:9000/user/phamvanvung/covid/continent_full.tsv"));

        Configuration validationConf = new Configuration(false);
        ChainMapper.addMapper(testJob, ValidMapper.class, LongWritable.class, Text.class, LongWritable.class, Text.class, validationConf);

        Configuration ansConf = new Configuration(false);
        ChainMapper.addMapper(testJob, CaseMapper.class, LongWritable.class, Text.class, Text.class, IntWritable.class, ansConf);

        testJob.setMapperClass(ChainMapper.class);

        testJob.setCombinerClass(CaseReduce.class);
        testJob.setReducerClass(CaseReduce.class);
        System.out.println("Driver Test for total case");
        testJob.setOutputKeyClass(Text.class);
        testJob.setOutputValueClass(IntWritable.class);
        FileInputFormat.addInputPath(testJob, inPath);
        FileOutputFormat.setOutputPath(testJob, outPath);
        
        Configuration eocmConf = new Configuration();
        Job eocmJob = Job.getInstance(eocmConf, "EOCM");

        eocmJob.setJarByClass(EOCM_Driver.class);

        eocmJob.setMapperClass(EffectivenessOfControlMeasuresMapper.class);
        eocmJob.setReducerClass(EffectivenessOfControlMeasuresReducer.class);
        
        eocmJob.setOutputKeyClass(Text.class);
        eocmJob.setOutputValueClass(Text.class);

        long time = new Date().getTime();
        Path eocmInputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path eocmOutputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/EOCM/" + time); //use run-timeas output folder
        
        FileInputFormat.addInputPath(eocmJob, eocmInputPath);
        FileOutputFormat.setOutputPath(eocmJob, eocmOutputPath);
        
        
        Configuration recoveryConf = new Configuration();
        Job recoveryJob = Job.getInstance(recoveryConf, "Recovery");

        recoveryJob.setJarByClass(Recovered_vs_totalCases_Driver.class);

        recoveryJob.setMapperClass(Recovered_vs_totalCases_Mapper.class);
        recoveryJob.setCombinerClass(Recovered_vs_totalCases_Reducer.class);
        recoveryJob.setReducerClass(Recovered_vs_totalCases_Reducer.class);

        recoveryJob.setOutputKeyClass(Text.class);
        recoveryJob.setOutputValueClass(Text.class);

        Path recoveryInputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path recoveryOutputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/recovered_vs_totalcases/" + new Date().getTime());

        FileInputFormat.addInputPath(recoveryJob, recoveryInputPath);
        FileOutputFormat.setOutputPath(recoveryJob, recoveryOutputPath);
        

        int vac = (vacJob.waitForCompletion(true))?0:1;
        int density = (densityJob.waitForCompletion(true))?0:1;
        int death = (deathJob.waitForCompletion(true))?0:1;
        int test = (testJob.waitForCompletion(true))?0:1;
        int eocm = (eocmJob.waitForCompletion(true))?0:1;
        int recovery = (recoveryJob.waitForCompletion(true))?0:1;
        int total =  vac + density + death + test + eocm + recovery;
        if (total == 0) {
        	System.exit(0);
        }
        else {
        	System.exit(1);
        }
        
        
    }
}
