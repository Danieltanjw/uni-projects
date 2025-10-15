/*
 * Done by: Daniel Tan
 */
package data_visualisation;

import java.io.*;
import java.util.ArrayList;
import java.util.StringTokenizer;

import org.apache.hadoop.io.Text;
import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.IntWritable;
import org.apache.hadoop.mapreduce.Mapper; 

public class EffectivenessOfControlMeasuresMapper extends Mapper<Object, Text, Text, Text>{
	    Text country = new Text();
	    Text dataset = new Text();
	    @Override
	    public void map(Object key, Text value, Context context) throws IOException, InterruptedException {
	        String[] parts = value.toString().split("\t", -1);
	        Double stringency = 0.0;
	        Integer totalcases = 0;
	        Integer totalPopulation = 0;
        	        if (parts[1] != "" && parts[1] !=null && parts[5] !=null
        	            && parts[5]!= "" && parts[8]!="" && parts[8] !=null) {
                	        country = new Text(parts[1]);
                	        if( parts[12] != "" && parts[12] !=null && parts[12].isEmpty() == false ){
                	            stringency = Double.parseDouble(parts[12]);
                        	    totalcases = Integer.parseInt(parts[5]);
                        	    totalPopulation = Integer.parseInt(parts[8]);
                        	    dataset.set(totalcases + "\t" + totalPopulation + "\t" + stringency);
                        	    context.write(country, dataset);
                	        }
                	        
        	        }
	  }
	}
