/*
 * Done by: Daniel Tan
 */
package data_visualisation;

import java.io.File;
import java.io.FileNotFoundException;
import java.util.ArrayList;
import java.util.Collection;
import java.util.Collections;
import java.util.Date;
import java.util.Scanner;

import org.apache.hadoop.conf.Configuration;
import org.apache.hadoop.fs.Path;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapred.TextInputFormat;
import org.apache.hadoop.mapreduce.Job;
import org.apache.hadoop.mapreduce.lib.input.FileInputFormat;
import org.apache.hadoop.mapreduce.lib.output.FileOutputFormat;

public class EOCM_Driver {

    public static void main(String[] args) throws Exception {
        // TODO Auto-generated method stub
        Configuration conf = new Configuration();
        Job job = Job.getInstance(conf, "Driver");

        job.setJarByClass(EOCM_Driver.class);

        job.setMapperClass(EffectivenessOfControlMeasuresMapper.class);
        job.setReducerClass(EffectivenessOfControlMeasuresReducer.class);
        
        job.setOutputKeyClass(Text.class);
        job.setOutputValueClass(Text.class);

        long time = new Date().getTime();
        Path inputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/input/new_2107_dataset_2.tsv");
        Path outputPath = new Path("hdfs://localhost:9000/user/phamvanvung/covid/EOCM/" + time); //use run-timeas output folder
        
        FileInputFormat.addInputPath(job, inputPath);
        FileOutputFormat.setOutputPath(job, outputPath);

        System.exit((job.waitForCompletion(true))? 0:1);
        
//        ArrayList<EOCM_Graph_Object> eocmList = new ArrayList<EOCM_Graph_Object>();
        

//        try {
//            // hard code path of txt file from OUTPUTPATH in driver.java	
//            // ingredient for parsing the barchart
//            File myObj = new File("hdfs://localhost:9000/user/phamvanvung/covid/EOCM/" + time + "/part-r-00000(1.5 kb, r3)");
//            Scanner myReader = new Scanner(myObj);
//            while (myReader.hasNextLine()) {
//      	    	// Read line by line
//                String data = myReader.nextLine();
//                if (data != null) {   
//                       String[] countrynames = data.split("\t", 2);
//                       String[] addData = countrynames[1].split("_");
//                       EOCM_Graph_Object ego = new EOCM_Graph_Object(countrynames[0], Double.parseDouble(addData[0]), Long.parseLong(addData[1]), Integer.parseInt(addData[2]), Integer.parseInt(addData[3]));
//                       eocmList.add(ego);	
//                 }
//                 myReader.close();
//            }
//           Collections.sort(eocmList, EOCM_Graph_Object.stringencyOrder);
//           ArrayList<EOCM_Graph_Object> top5Stringency = new ArrayList<EOCM_Graph_Object>();
// 	   for(int i = 0; i<5; i++){
// 	      top5Stringency.add(eocmList.get(i));
// 	   }
// 	   System.out.println(top5Stringency.get(0).getCountry());
//        }catch (FileNotFoundException e) {
//             System.out.println("An error occurred.");
//             e.printStackTrace();
//         }
        	
            
        }

}