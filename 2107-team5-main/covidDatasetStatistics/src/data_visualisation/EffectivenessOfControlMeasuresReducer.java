/*
 * Done by: Daniel Tan
 */
package data_visualisation;

import java.io.IOException;
import java.math.RoundingMode;
import java.text.DecimalFormat;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.Collections;
import java.util.HashMap;
import java.util.Iterator;
import java.util.List;
import java.util.StringTokenizer;
import java.util.Map.Entry;

import org.apache.hadoop.io.DoubleWritable;
import org.apache.hadoop.io.Text;
import org.apache.hadoop.mapreduce.Reducer;
import org.apache.hadoop.mapreduce.Reducer.Context;

public class EffectivenessOfControlMeasuresReducer extends Reducer<Text, Text, Text, Text> {
    Text dataHolder = new Text("");
    @Override
    public void reduce(Text key, Iterable<Text> values,Context context) throws IOException, InterruptedException {
	Double stringency = 0.0;
	HashMap<Double, String> hmap = new HashMap<Double, String>();
	for (Text t : values){
	    String parts[] = t.toString().split("\t");
	    if (parts[0]!= "" && parts[1] != "" && parts[2] != ""){
		DecimalFormat df = new DecimalFormat("#.######");
		df.setRoundingMode(RoundingMode.CEILING);
		String tcTotpS = df.format(Double.parseDouble(parts[1])/ Double.parseDouble(parts[0])*100) ;
		stringency = Double.parseDouble(parts[2]);
		String tpopulation = parts[0];
		String tcase = parts[1];
		if(stringency != 0.0 && stringency.toString().length() > 0){
		    String tempSent =key.toString() + stringency.toString() + "_" + tcTotpS.toString() +"_" +  tcase + "_" + tpopulation;
		    System.out.println(tempSent);
		    dataHolder.set(stringency.toString() + "_" + tcTotpS.toString() +"_" +  tcase + "_" + tpopulation);
		}
	    }
	}
	context.write(key, dataHolder);
    }
}
